import { unauthenticated } from "./gateway";
import { AuthRequest, AuthResponse, RegisterRequest } from "./types";

export const authService = {
  login: (data: AuthRequest) =>
    unauthenticated.post<AuthResponse>("/api/auth/login", data).then((res) => res.data),

  register: (data: RegisterRequest) =>
    unauthenticated.post<AuthResponse>("/api/auth/register", data).then((res) => res.data),
};
