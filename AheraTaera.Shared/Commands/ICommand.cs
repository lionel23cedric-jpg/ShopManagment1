namespace AheraTaera.Shared.Commands
{
    public interface ICommand
    {
        void Execute();
        void Undo();
    }
}
