using System.Text.Json;
using tp_TODO.Models;
using tp_TODO.ViewModels;
using tp_TODO.Mappers;


namespace tp_TODO.Services
{
    public class TodoService
    {
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly TodoMapper mapper;

        public TodoService(IHttpContextAccessor httpContextAccessor, TodoMapper mapper)
        {
            this.httpContextAccessor = httpContextAccessor;
            this.mapper = mapper;
        }

        private HttpContext HttpContext =>
            httpContextAccessor.HttpContext
            ?? throw new InvalidOperationException("HttpContext n'est pas disponible");

        public void AddTodo(AddTodoVm todoVm)
        {
            List<Todo> todos = GetAllTodos();
            todos.Add(mapper.ToModel(todoVm));

            string todosJson = JsonSerializer.Serialize(todos);
            HttpContext.Session.SetString("Todos", todosJson);
        }

        public List<Todo> GetAllTodos()
        {
            string todosJson = HttpContext.Session.GetString("Todos");
            if (todosJson == null)
            {
                return new List<Todo>();
            }

            return JsonSerializer.Deserialize<List<Todo>>(todosJson) ?? new List<Todo>();
        }

        public Todo GetByTitle(string title)
        {
            List<Todo> todos = GetAllTodos();
            return todos.FirstOrDefault(t => t.Title == title);
        }

        public TodoEditVm GetEditVmByTitle(string title)
        {
            Todo todo = GetByTitle(title);
            return mapper.ToEditVm(todo);
        }

        public void EditTodo(TodoEditVm vm)
        {
            List<Todo> todos = GetAllTodos();

            foreach (Todo todo in todos)
            {
                if (todo.Title == vm.Title)
                {
                    todo.Desc = vm.Desc;
                    todo.DateLimit = vm.DateLimit;
                    todo.State = vm.State;
                }
            }

            string todosJson = JsonSerializer.Serialize(todos);
            HttpContext.Session.SetString("Todos", todosJson);
        }

        public void DeleteTodoByTitle(string title)
        {
            List<Todo> todos = GetAllTodos();

            if (todos.RemoveAll(t => t.Title == title) > 0)
            {
                string todosJson = JsonSerializer.Serialize(todos);
                HttpContext.Session.SetString("Todos", todosJson);
            }
        }
    }
}
