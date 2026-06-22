using System;
using System.IO;

namespace RxCsvToJson;

public class RxFsEvents(string folder) : IObservable<FileSystemEventArgs>
{
    public IDisposable Subscribe(IObserver<FileSystemEventArgs> observer)
    {
        FileSystemWatcher watcher = new(folder);
        
        object sync = new();
        var onErrorAlreadyCalled = false;

        watcher.Created += SendToObserver;
        watcher.Changed += SendToObserver;
        watcher.Renamed += SendToObserver;
        watcher.Deleted += SendToObserver;

        watcher.Error += (_, e) =>
        {
            lock (sync)
            {
                if (onErrorAlreadyCalled) return;
                observer.OnError(e.GetException());
                onErrorAlreadyCalled = true; 
                watcher.Dispose();
            }
        };

        watcher.EnableRaisingEvents = true;

        return watcher;

        void SendToObserver(object _, FileSystemEventArgs e)
        {
            lock (sync)
            {
                if (!onErrorAlreadyCalled)
                {
                    observer.OnNext(e); 
                }
            }
        }
    }
}