import { ComponentFixture, TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { AppComponent } from './app.component';
import { TodoService } from './services/todo.service';
import { TodoItem } from './models/todo-item.model';

describe('AppComponent', () => {
  let component: AppComponent;
  let fixture: ComponentFixture<AppComponent>;
  let httpMock: HttpTestingController;
  let todoService: TodoService;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AppComponent, HttpClientTestingModule]
    }).compileComponents();

    fixture = TestBed.createComponent(AppComponent);
    component = fixture.componentInstance;
    httpMock = TestBed.inject(HttpTestingController);
    todoService = TestBed.inject(TodoService);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should create the app', () => {
    expect(component).toBeTruthy();
  });

  it('should load todos on init', () => {
    const mockTodos: TodoItem[] = [
      { id: '1', title: 'Test Todo 1', createdAt: new Date().toISOString() },
      { id: '2', title: 'Test Todo 2', createdAt: new Date().toISOString() }
    ];

    component.ngOnInit();

    const req = httpMock.expectOne('/api/todos');
    expect(req.request.method).toBe('GET');
    req.flush(mockTodos);

    expect(component.todos).toEqual(mockTodos);
    expect(component.loading).toBe(false);
  });

  it('should add a new todo', () => {
    const newTodo: TodoItem = {
      id: '3',
      title: 'New Todo',
      createdAt: new Date().toISOString()
    };

    component.newTodoTitle = 'New Todo';
    component.addTodo();

    const req = httpMock.expectOne('/api/todos');
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({ title: 'New Todo' });
    req.flush(newTodo);

    expect(component.todos).toContain(newTodo);
    expect(component.newTodoTitle).toBe('');
  });

  it('should not add todo with empty title', () => {
    component.newTodoTitle = '   ';
    const initialTodosLength = component.todos.length;

    component.addTodo();

    expect(component.todos.length).toBe(initialTodosLength);
    expect(component.error).toBe('Please enter a todo title');
  });

  it('should delete a todo', () => {
    const todoToDelete: TodoItem = {
      id: '1',
      title: 'To Delete',
      createdAt: new Date().toISOString()
    };
    component.todos = [todoToDelete];

    component.deleteTodo('1');

    const req = httpMock.expectOne('/api/todos/1');
    expect(req.request.method).toBe('DELETE');
    req.flush(null, { status: 204, statusText: 'No Content' });

    expect(component.todos.length).toBe(0);
  });
});

