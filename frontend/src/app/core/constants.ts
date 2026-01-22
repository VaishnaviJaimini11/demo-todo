export const API_CONFIG = {
    BASE_URL: 'https://localhost:7000/api',
    ENDPOINTS: {
        AUTH: {
            BASE: '/auth',
            REGISTER: '/auth/register',
            LOGIN: '/auth/login'
        },
        TODOS: '/todos'
    }
} as const;

export const STORAGE_KEYS = {
    TOKEN: 'token'
} as const;

export const ROUTES = {
    LOGIN: '/login',
    REGISTER: '/register',
    TODOS: '/todos',
    ROOT: '/'
} as const;

export const MESSAGES = {
    ERRORS: {
        LOGIN_FAILED: 'Login failed. Please check your credentials.',
        REGISTRATION_FAILED: 'Registration failed. User may already exist.',
        LOAD_TODOS_FAILED: 'Failed to load todos.',
        CREATE_TODO_FAILED: 'Failed to create todo.',
        UPDATE_TODO_FAILED: 'Failed to update todo.',
        DELETE_TODO_FAILED: 'Failed to delete todo.'
    },
    SUCCESS: {
        LOGIN_SUCCESS: 'Login successful!',
        REGISTRATION_SUCCESS: 'Registration successful!',
        TODO_CREATED: 'Todo created successfully.',
        TODO_UPDATED: 'Todo updated successfully.',
        TODO_DELETED: 'Todo deleted successfully.'
    }
} as const;
