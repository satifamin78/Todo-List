import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TodoService } from './services/todo.service';
import { TodoItem } from './models/todo-item.model';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent implements OnInit {
  todos: TodoItem[] = [];
  newTodoTitle: string = '';
  loadingList: boolean = false;
  saving: boolean = false;
  error: string | null = null;

  constructor(private todoService: TodoService) { }

  ngOnInit(): void {
    this.loadTodos();
  }

  loadTodos(): void {
    this.loadingList = true;
    this.error = null;
    
    this.todoService.getAllTodos().subscribe({
      next: (todos) => {
        this.todos = todos;
        this.loadingList = false;
      },
      error: (err) => {
        this.error = 'Failed to load todos. Please make sure the backend is running.';
        this.loadingList = false;
        console.error('Error loading todos:', err);
      }
    });
  }

  addTodo(): void {
    const title = this.newTodoTitle.trim();
    
    if (!title) {
      this.error = 'Please enter a todo title';
      return;
    }

    if (title.length > 200) {
      this.error = 'Todo title must be 200 characters or less';
      return;
    }

    this.saving = true;
    this.error = null;

    this.todoService.createTodo(title).subscribe({
      next: (todo) => {
        this.todos.push(todo);
        this.newTodoTitle = '';
        this.saving = false;
      },
      error: (err) => {
        this.error = 'Failed to add todo. Please try again.';
        this.saving = false;
        console.error('Error adding todo:', err);
      }
    });
  }

  deleteTodo(id: string): void {
    this.saving = true;
    this.error = null;

    this.todoService.deleteTodo(id).subscribe({
      next: () => {
        this.todos = this.todos.filter(todo => todo.id !== id);
        this.saving = false;
      },
      error: (err) => {
        this.error = 'Failed to delete todo. Please try again.';
        this.saving = false;
        console.error('Error deleting todo:', err);
      }
    });
  }

  formatDate(dateString: string): string {
    const date = new Date(dateString);
    return date.toLocaleString();
  }
}

