using Entitiess;

namespace ToDoList.Models
{
    public class ToDoListViewModel
    {
        public required IEnumerable<Item> Items { get; init; }
        //init: chỉ cho đặt lại giá trị của nó khi tạo object từ class đó
    }
}
