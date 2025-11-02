# State - Патерн Проєктування

Патерн State дозволяє змінювати поведінку об’єкта в залежності від його внутрішнього стану.  
Об’єкт поводиться по-різному, коли його стан змінюється, без зміни його класу.

## Ідея

- **Context** зберігає поточний стан.
- Кожен стан реалізує інтерфейс **IState**.
- Context делегує роботу поточному стану.
- Коли стан змінюється, поведінка Context змінюється автоматично.

## Структура

| Елемент    | Опис |
|-----------|------|
| `IState`  | Інтерфейс для всіх станів |
| `StateA`, `StateB` | Конкретні стани з власною поведінкою |
| `Context` | Об’єкт, поведінка якого залежить від стану |
| Клієнт    | Викликає методи Context, не турбуючись про внутрішній стан |

## Код

```csharp
interface IState { void Handle(Context c); }

class StateA : IState {
    public void Handle(Context c) {
        Console.WriteLine("StateA -> B");
        c.State = new StateB();
    }
}

class StateB : IState {
    public void Handle(Context c) {
        Console.WriteLine("StateB -> A");
        c.State = new StateA();
    }
}

class Context {
    public IState State;
    public Context(IState s) { State = s; }
    public void Request() => State.Handle(this);
}

class Program {
    static void Main() {
        var c = new Context(new StateA());
        c.Request();
        c.Request();
    }
}
