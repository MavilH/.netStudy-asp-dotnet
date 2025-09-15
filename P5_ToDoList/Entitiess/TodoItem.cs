namespace Entitiess
{
    public class TodoItem
    {
        public int Id { get; set; }
        public string Text { get; set; } = String.Empty;

        public bool IsCompleted { get; set; }
    }
}
