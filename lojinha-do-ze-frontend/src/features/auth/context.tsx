"use client";

import { createContext } from "react";
import { AuthResponse, AuthRequest, RegisterRequest } from "@/services/types";

export interface AuthContextData {
  user: Omit<AuthResponse, "token"> | null;
  token: string | null;
  isAuthenticated: boolean;
  isLoading: boolean;
  login: (data: AuthRequest) => Promise<void>;
  register: (data: RegisterRequest) => Promise<void>;
  logout: () => void;
}

export const AuthContext = createContext<AuthContextData>({} as AuthContextData);
