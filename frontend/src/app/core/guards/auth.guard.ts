import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../services/auth.service';
import { ROUTES } from '../constants';

export const authGuard = () => {
    const authService = inject(AuthService);
    const router = inject(Router);

    if (authService.getToken()) {
        return true;
    }

    router.navigate([ROUTES.LOGIN]);
    return false;
};
