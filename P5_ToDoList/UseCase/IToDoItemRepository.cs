using Entitiess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UseCase
{
    public interface IToDoItemRepository
    {
        IEnumerable<TodoItem> GetItems();
        void Add(TodoItem item);

        TodoItem? GetByID(int id);
        void Update(TodoItem item);
        void Delete(int id);
    }
}
