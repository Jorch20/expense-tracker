import type {
    LoginRequest,
    LoginResponse,
    RegisterRequest,
  } from "../types/auth";
  
  const API_URL =
    "https://localhost:7155/api";
  
  export async function login(
    request: LoginRequest
  ): Promise<LoginResponse> {
    const response = await fetch(
      `${API_URL}/auth/login`,
      {
        method: "POST",
        headers: {
          "Content-Type":
            "application/json",
        },
        body: JSON.stringify(request),
      }
    );
  
    if (!response.ok) {
      throw new Error(
        "Invalid credentials."
      );
    }
  
    return await response.json();
  }
  
  export async function register(
    request: RegisterRequest
  ): Promise<void> {
    const response = await fetch(
      `${API_URL}/auth/register`,
      {
        method: "POST",
        headers: {
          "Content-Type":
            "application/json",
        },
        body: JSON.stringify(request),
      }
    );
  
    if (!response.ok) {
      throw new Error(
        "Unable to register user."
      );
    }
  }