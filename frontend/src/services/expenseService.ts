import type {
    Expense,
    CreateExpenseRequest,
    UpdateExpenseRequest,
  } from "../types/expense";
  
  const API_URL =
    "https://localhost:7155/api";
  
  function getAuthHeaders() {
    const token =
      localStorage.getItem("token");
  
    return {
      "Content-Type":
        "application/json",
      Authorization:
        `Bearer ${token}`,
    };
  }
  
  export async function getExpenses(): Promise<Expense[]> {
    const response =
      await fetch(
        `${API_URL}/expenses`,
        {
          headers:
            getAuthHeaders(),
        }
      );
  
    if (!response.ok) {
      throw new Error(
        "Unable to load expenses."
      );
    }
  
    return await response.json();
  }
  
  export async function createExpense(
    request: CreateExpenseRequest
  ): Promise<void> {
    const response =
      await fetch(
        `${API_URL}/expenses`,
        {
          method: "POST",
          headers:
            getAuthHeaders(),
          body:
            JSON.stringify(request),
        }
      );
  
    if (!response.ok) {
      throw new Error(
        "Unable to create expense."
      );
    }
  }
  
  export async function updateExpense(
    id: string,
    request: UpdateExpenseRequest
  ): Promise<void> {
    const response =
      await fetch(
        `${API_URL}/expenses/${id}`,
        {
          method: "PUT",
          headers:
            getAuthHeaders(),
          body:
            JSON.stringify(request),
        }
      );
  
    if (!response.ok) {
      throw new Error(
        "Unable to update expense."
      );
    }
  }
  
  export async function deleteExpense(
    id: string
  ): Promise<void> {
    const response =
      await fetch(
        `${API_URL}/expenses/${id}`,
        {
          method: "DELETE",
          headers:
            getAuthHeaders(),
        }
      );
  
    if (!response.ok) {
      throw new Error(
        "Unable to delete expense."
      );
    }
  }