using System.Data;

namespace KooliProjekt.Application.Behaviors
{
    public interface ITransactional
    {
        IsolationLevel IsolationLevel => IsolationLevel.ReadCommitted;
    }
}