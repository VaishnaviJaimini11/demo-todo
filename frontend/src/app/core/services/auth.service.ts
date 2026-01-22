import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { Router } from '@angular/router';
import { AuthResponse, LoginRequest, RegisterRequest } from '../models/models';
import { API_CONFIG, STORAGE_KEYS, ROUTES } from '../constants';

@Injectable({
    providedIn: 'root'
})
export class AuthService {
    private isAuthenticatedSubject = new BehaviorSubject<boolean>(this.hasToken());

    isAuthenticated$ = this.isAuthenticatedSubject.asObservable();

    constructor(private http: HttpClient, private router: Router) { }

    register(request: RegisterRequest): Observable<AuthResponse> {
        return this.http.post<AuthResponse>(`${API_CONFIG.BASE_URL}${API_CONFIG.ENDPOINTS.AUTH.REGISTER}`, request).pipe(
            tap(response => this.setToken(response.token))
        );
    }

    login(request: LoginRequest): Observable<AuthResponse> {
        return this.http.post<AuthResponse>(`${API_CONFIG.BASE_URL}${API_CONFIG.ENDPOINTS.AUTH.LOGIN}`, request).pipe(
            tap(response => this.setToken(response.token))
        );
    }

    logout(): void {
        localStorage.removeItem(STORAGE_KEYS.TOKEN);
        this.isAuthenticatedSubject.next(false);
        this.router.navigate([ROUTES.LOGIN]);
    }

    getToken(): string | null {
        return localStorage.getItem(STORAGE_KEYS.TOKEN);
    }

    private setToken(token: string): void {
        localStorage.setItem(STORAGE_KEYS.TOKEN, token);
        this.isAuthenticatedSubject.next(true);
    }

    private hasToken(): boolean {
        return !!this.getToken();
    }
}
