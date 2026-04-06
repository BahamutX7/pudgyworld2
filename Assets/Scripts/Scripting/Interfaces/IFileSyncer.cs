using System.Threading.Tasks;
using UnityEngine;

public interface IFileSyncer
{
    public Task PullAsync(string fileName);
    public Task PushAsync(string fileName);
}
