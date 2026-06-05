export interface Expense {
    id: string;
    description: string;
    amount: number;
    expenseDate: string;
  }
  
  export interface CreateExpenseRequest {
    description: string;
    amount: number;
    expenseDate: string;
  }
  
  export interface UpdateExpenseRequest {
    description: string;
    amount: number;
    expenseDate: string;
  }