import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { TodoService } from './todo.service';
import { TodoItem } from '../models/todo-item.model';

describe('TodoService', () => {
  let service: TodoService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      providers: [TodoService]
    });
    service = TestBed.inject(TodoService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should fetch all todos', () => {
    const mockTodos: TodoItem[] = [
      { id: '1', title: 'Test 1', createdAt: '2024-01-01T00:00:00Z' },
      { id: '2', title: 'Test 2', createdAt: '2024-01-02T00:00:00Z' }
    ];

    service.getAllTodos().subscribe(todos => {
      expect(todos.length).toBe(2);
      expect(todos).toEqual(mockTodos);
    });

    const req = httpMock.expectOne('/api/todos');
    expect(req.request.method).toBe('GET');
    req.flush(mockTodos);
  });

  it('should create a todo', () => {
    const newTodo: TodoItem = {
      id: '3',
      title: 'New Todo',
      createdAt: '2024-01-03T00:00:00Z'
    };

    service.createTodo('New Todo').subscribe(todo => {
      expect(todo).toEqual(newTodo);
    });

    const req = httpMock.expectOne('/api/todos');
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({ title: 'New Todo' });
    req.flush(newTodo);
  });

  it('should delete a todo', () => {
    service.deleteTodo('1').subscribe(() => {
      // Success
    });

    const req = httpMock.expectOne('/api/todos/1');
    expect(req.request.method).toBe('DELETE');
    req.flush(null, { status: 204, statusText: 'No Content' });
  });

  it('should handle errors', () => {
    service.getAllTodos().subscribe({
      next: () => fail('should have failed'),
      error: (error) => {
        expect(error).toBeTruthy();
      }
    });

    const req = httpMock.expectOne('/api/todos');
    req.error(new ErrorEvent('Network error'));
  });
});

