using System;
using Timmier.Models;

namespace Timmier.Links;

// Интерфейс для внешних взаимодействий с линками.
// В частности чтобы можно было удобно итерировать и отписываться от одноразовых сигналов.
public interface IEditorLink
{
    public event Action<TimerData> Completed;

    public event Action Cancelled;
    public void CompleteRequest(TimerData data);

    public void Cancel();
}
