using Entitiess;
using Infratructure;
using UseCase;

namespace TestProject
{
    public class UnitTest1
    {
        [Fact]
        public void CreateTodoItem_And_Set_Completed_Test()
        {
            var mockRepository = new InMemoryToDoItemRepository();
            var todoListManager = new ToDoListManager(mockRepository);

            var todoItem = new TodoItem { Id = 1, Text = "Test Item", IsCompleted = false };

            todoListManager.AddTodoItem(todoItem);
            todoListManager.MarkComplete(1);

            Assert.True(todoListManager.GetTodoItems().First().IsCompleted);
        }
    }
}
