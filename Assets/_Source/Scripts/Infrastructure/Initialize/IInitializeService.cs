using Cysharp.Threading.Tasks;

namespace _Source.Scripts.Infrastructure.Initialize
{
    public interface IInitializeService
    {
        UniTask InitializeAsync();
    }
}