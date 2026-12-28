namespace IconGenerator.Shared;

// Stage outside the projects so temporary sources never enter the SDK compile glob.
public sealed class GenerationOutput(string root) : IDisposable
{
    private readonly string _stage = Path.Combine(root, $".iconica-{Guid.NewGuid():N}");
    private readonly List<(string Source, string Target, bool Directory)> _entries = [];
    private bool _preserve;

    public string StageDirectory(string target)
    {
        var source = Path.Combine(_stage, _entries.Count.ToString());
        Directory.CreateDirectory(source);
        _entries.Add((source, target, true));
        return source;
    }

    public async Task StageFileAsync(string target, string content)
    {
        var existing = _entries.FindIndex(entry => !entry.Directory && entry.Target == target);
        if (existing >= 0)
        {
            await File.WriteAllTextAsync(_entries[existing].Source, content);
            return;
        }
        var source = Path.Combine(_stage, _entries.Count.ToString());
        await File.WriteAllTextAsync(source, content);
        _entries.Add((source, target, false));
    }

    public string? ReadStagedFile(string target)
    {
        var entry = _entries.FirstOrDefault(entry => !entry.Directory && entry.Target == target);
        if (entry.Source != null) return File.ReadAllText(entry.Source);
        return File.Exists(target) ? File.ReadAllText(target) : null;
    }

    public void Publish()
    {
        var undo = new Stack<Action>();
        try
        {
            foreach (var (source, target, directory) in _entries)
            {
                Action<string, string> move = directory ? Directory.Move : File.Move;
                if (directory ? Directory.Exists(target) : File.Exists(target))
                {
                    var backup = source + ".old";
                    move(target, backup);
                    undo.Push(() => move(backup, target));
                }

                move(source, target);
                undo.Push(() => move(target, source));
            }
        }
        catch
        {
            while (undo.TryPop(out var restore))
            {
                try { restore(); }
                catch (Exception e)
                {
                    _preserve = true;
                    Console.Error.WriteLine($"Rollback failed. Recovery files in {_stage}: {e.Message}");
                }
            }
            throw;
        }
    }

    public void Dispose()
    {
        if (!_preserve && Directory.Exists(_stage)) Directory.Delete(_stage, recursive: true);
    }
}
