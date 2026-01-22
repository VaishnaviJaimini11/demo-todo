import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { TodoService } from '../../../core/services/todo.service';
import { AuthService } from '../../../core/services/auth.service';
import { Todo, CreateTodo, UpdateTodo } from '../../../core/models/models';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzLayoutModule } from 'ng-zorro-antd/layout';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzPopconfirmModule } from 'ng-zorro-antd/popconfirm';

@Component({
  selector: 'app-todo-list',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    NzTableModule,
    NzButtonModule,
    NzModalModule,
    NzFormModule,
    NzInputModule,
    NzCheckboxModule,
    NzLayoutModule,
    NzIconModule,
    NzPopconfirmModule
  ],
  templateUrl: './todo-list.component.html',
  styleUrls: ['./todo-list.component.css']
})
export class TodoListComponent implements OnInit {
  todos: Todo[] = [];
  loading = false;
  isModalVisible = false;
  modalTitle = '';
  todoForm: FormGroup;
  isEditMode = false;
  currentTodoId: number | null = null;

  constructor(
    private fb: FormBuilder,
    private todoService: TodoService,
    private authService: AuthService,
    private message: NzMessageService
  ) {
    this.todoForm = this.fb.group({
      title: ['', Validators.required],
      description: [''],
      isCompleted: [false]
    });
  }

  ngOnInit(): void {
    this.loadTodos();
  }

  loadTodos(): void {
    this.loading = true;
    this.todoService.getTodos().subscribe({
      next: (data) => {
        this.todos = data;
        this.loading = false;
      },
      error: () => {
        this.message.error('Failed to load todos');
        this.loading = false;
      }
    });
  }

  showAddModal(): void {
    this.isEditMode = false;
    this.modalTitle = 'Add Todo';
    this.todoForm.reset({ isCompleted: false });
    this.isModalVisible = true;
  }

  showEditModal(todo: Todo): void {
    this.isEditMode = true;
    this.modalTitle = 'Edit Todo';
    this.currentTodoId = todo.id;
    this.todoForm.patchValue(todo);
    this.isModalVisible = true;
  }

  handleOk(): void {
    if (this.todoForm.valid) {
      if (this.isEditMode && this.currentTodoId) {
        const updateData: UpdateTodo = this.todoForm.value;
        this.todoService.updateTodo(this.currentTodoId, updateData).subscribe({
          next: () => {
            this.message.success('Todo updated successfully');
            this.loadTodos();
            this.handleCancel();
          },
          error: () => {
            this.message.error('Failed to update todo');
          }
        });
      } else {
        const createData: CreateTodo = {
          title: this.todoForm.value.title,
          description: this.todoForm.value.description
        };
        this.todoService.createTodo(createData).subscribe({
          next: () => {
            this.message.success('Todo created successfully');
            this.loadTodos();
            this.handleCancel();
          },
          error: () => {
            this.message.error('Failed to create todo');
          }
        });
      }
    }
  }

  handleCancel(): void {
    this.isModalVisible = false;
    this.todoForm.reset();
    this.currentTodoId = null;
  }

  deleteTodo(id: number): void {
    this.todoService.deleteTodo(id).subscribe({
      next: () => {
        this.message.success('Todo deleted successfully');
        this.loadTodos();
      },
      error: () => {
        this.message.error('Failed to delete todo');
      }
    });
  }

  logout(): void {
    this.authService.logout();
  }
}
