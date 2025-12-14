using tp_TODO.Models;
using tp_TODO.ViewModels;

namespace tp_TODO.Mappers
{
    public class TodoMapper
    {
        public Todo ToModel(AddTodoVm vm)
        {
            return new Todo
            {
                Title = vm.title,
                Desc = vm.desc,
                DateLimit = vm.dateLimit,
                State = vm.state
            };
        }

        public TodoEditVm ToEditVm(Todo todo)
        {
            if (todo == null) return null;

            return new TodoEditVm
            {
                Title = todo.Title,
                Desc = todo.Desc,
                DateLimit = todo.DateLimit,
                State = todo.State
            };
        }
    }
}
