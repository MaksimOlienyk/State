interface IState { void Handle(Context c); }

class StateA : IState
{
    public void Handle(Context c) { Console.WriteLine("StateA -> B"); c.State = new StateB(); }
}
class StateB : IState
{
    public void Handle(Context c) { Console.WriteLine("StateB -> A"); c.State = new StateA(); }
}

class Context
{
    public IState State;
    public Context(IState s) { State = s; }
    public void Request() => State.Handle(this);
}

class Program
{
    static void Main()
    {
        var c = new Context(new StateA());
        c.Request(); c.Request();
    }
}

