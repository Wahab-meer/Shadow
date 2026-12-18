using System.IO;
using NAudio.Wave;

namespace SHADOW;

/// <summary>
/// Lightweight Windows microphone capture and WAV playback adapter.
/// Recording is explicit: SHADOW never opens a microphone until StartRecording is called.
/// </summary>
public sealed class WindowsAudioDeviceService : IDisposable
{
    private readonly object _sync = new();
    private WaveInEvent? _input;
    private WaveFileWriter? _writer;
    private MemoryStream? _recording;
    private TaskCompletionSource<StoppedEventArgs>? _recordingStopped;
    private bool _disposed;

    public static IReadOnlyList<string> GetInputDevices()
    {
        var devices = new List<string>();
        for (var i = 0; i < WaveIn.DeviceCount; i++)
            devices.Add(WaveIn.GetCapabilities(i).ProductName);
        return devices;
    }

    public static IReadOnlyList<string> GetOutputDevices()
    {
        var devices = new List<string>();
        for (var i = 0; i < WaveOut.DeviceCount; i++)
            devices.Add(WaveOut.GetCapabilities(i).ProductName);
        return devices;
    }

    public void StartRecording(int deviceNumber = 0)
    {
        lock (_sync)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            if (_input is not null)
                throw new InvalidOperationException("A microphone recording is already active.");
            if (WaveIn.DeviceCount == 0)
                throw new InvalidOperationException("Windows did not report an available microphone.");
            if (deviceNumber < 0 || deviceNumber >= WaveIn.DeviceCount)
                throw new ArgumentOutOfRangeException(nameof(deviceNumber), "The selected microphone is not available.");

            _recording = new MemoryStream();
            _writer = new WaveFileWriter(_recording, new WaveFormat(16000, 16, 1));
            _recordingStopped = new TaskCompletionSource<StoppedEventArgs>(
                TaskCreationOptions.RunContinuationsAsynchronously);

            _input = new WaveInEvent
            {
                DeviceNumber = deviceNumber,
                WaveFormat = new WaveFormat(16000, 16, 1),
                BufferMilliseconds = 100
            };
            _input.DataAvailable += OnDataAvailable;
            _input.RecordingStopped += OnRecordingStopped;
            try
            {
                _input.StartRecording();
            }
            catch
            {
                _input.DataAvailable -= OnDataAvailable;
                _input.RecordingStopped -= OnRecordingStopped;
                _input.Dispose();
                _input = null;
                _writer.Dispose();
                _writer = null;
                _recording.Dispose();
                _recording = null;
                _recordingStopped = null;
                throw;
            }
        }
    }

    public async Task<byte[]> StopRecordingAsync()
    {
        Task<StoppedEventArgs> stopped;
        lock (_sync)
        {
            var input = _input ?? throw new InvalidOperationException("No microphone recording is active.");
            stopped = _recordingStopped!.Task;
            input.StopRecording();
        }

        var result = await stopped.ConfigureAwait(false);
        lock (_sync)
        {
            _writer?.Flush();
            _writer?.Dispose();
            _writer = null;
            var bytes = _recording?.ToArray() ?? [];
            _recording?.Dispose();
            _recording = null;
            _input?.Dispose();
            _input = null;
            _recordingStopped = null;

            if (result.Exception is not null)
                throw new InvalidOperationException("Microphone recording failed.", result.Exception);
            if (bytes.Length <= 44)
                throw new InvalidOperationException("The microphone did not capture any audio.");
            return bytes;
        }
    }

    public async Task PlayWavAsync(byte[] wavAudio, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(wavAudio);
        if (wavAudio.Length <= 44)
            throw new ArgumentException("A non-empty WAV audio buffer is required.", nameof(wavAudio));

        using var stream = new MemoryStream(wavAudio, writable: false);
        using var reader = new WaveFileReader(stream);
        using var output = new WaveOutEvent();
        var completion = new TaskCompletionSource<StoppedEventArgs>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        output.PlaybackStopped += (_, args) => completion.TrySetResult(args);
        output.Init(reader);
        output.Play();

        using var registration = cancellationToken.Register(() =>
        {
            try { output.Stop(); } catch (ObjectDisposedException) { }
        });

        var result = await completion.Task.WaitAsync(cancellationToken).ConfigureAwait(false);
        if (result.Exception is not null)
            throw new InvalidOperationException("Audio playback failed.", result.Exception);
    }

    private void OnDataAvailable(object? sender, WaveInEventArgs args)
    {
        lock (_sync)
            _writer?.Write(args.Buffer, 0, args.BytesRecorded);
    }

    private void OnRecordingStopped(object? sender, StoppedEventArgs args) =>
        _recordingStopped?.TrySetResult(args);

    public void Dispose()
    {
        lock (_sync)
        {
            if (_disposed) return;
            _disposed = true;
            if (_input is not null)
            {
                try { _input.StopRecording(); } catch (InvalidOperationException) { }
                _input.DataAvailable -= OnDataAvailable;
                _input.RecordingStopped -= OnRecordingStopped;
                _input.Dispose();
                _input = null;
            }
            _writer?.Dispose();
            _writer = null;
            _recording?.Dispose();
            _recording = null;
        }
    }
}
