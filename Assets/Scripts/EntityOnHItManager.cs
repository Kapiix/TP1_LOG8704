using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public static class EntityOnHItManager
{
    public static async void OnHitHandleNonTread(Entity source, Entity target)
    {
        //foreach (var effet in source)
        //{
        //    //
        //}
    }
    private static readonly SemaphoreSlim _lock = new(1, 1);
    private static bool q1InUse = false;
    private static int QUEUE_CAPACITY = 100;
    private static Queue<(Entity, Entity)> q1 = new Queue<(Entity, Entity)>(QUEUE_CAPACITY);
    private static Queue<(Entity, Entity)> q2 = new Queue<(Entity, Entity)>(QUEUE_CAPACITY);
    private static Queue<(Entity, Entity)> availableQueue = q1;

    private static Thread thread = new Thread(ProcessQueue){ IsBackground = true,  Name = "EntityHitProcessor"};


    public static async Task OnHitHandle(Entity source, Entity target)
    {
        await _lock.WaitAsync();
        try
        {
            if (availableQueue.Count >= QUEUE_CAPACITY)
            {
                string message =
                $"FATAL: EntityOnHitManager queue overflow!\n" +
                $"Capacity: {QUEUE_CAPACITY}\n" +
                $"Queue count: {availableQueue.Count}\n" +
                $"Source: {source}\n" +
                $"Target: {target}";
                Debug.LogError(message);
                Application.Quit();
            }
            availableQueue.Enqueue((source, target));
        }
        finally
        {
            _lock.Release();
        }
    }

    private static async Task SwapAvailableQueue()
    {
        await _lock.WaitAsync();
        try
        {
            if (!q1InUse)
            {
                q1InUse = true;
                availableQueue = q1;
            }
            else
            {
                q1InUse = false;
                availableQueue = q2;
            }
        }
        finally
        {
            _lock.Release();
        }
    }

    private static void ProcessQueue()
    {
        while (true)
        {

        }
    }
}
