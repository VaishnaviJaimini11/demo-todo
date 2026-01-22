import { Routes } from '@angular/router';
import { LoginComponent } from './features/auth/login/login.component';
import { RegisterComponent } from './features/auth/register/register.component';
import { TodoListComponent } from './features/todo/todo-list/todo-list.component';
import { authGuard } from './core/guards/auth.guard';
import { ROUTES } from './core/constants';

export const routes: Routes = [
    { path: '', redirectTo: ROUTES.LOGIN, pathMatch: 'full' },
    { path: 'login', component: LoginComponent },
    { path: 'register', component: RegisterComponent },
    { path: 'todos', component: TodoListComponent, canActivate: [authGuard] },
    { path: '**', redirectTo: ROUTES.LOGIN }
];
