import {
    useEffect,
    useState,
} from "react";

import Layout from "../../components/Layout/Layout";
import Navbar from "../../components/Navbar/Navbar";

import type {
    Expense,
    CreateExpenseRequest,
} from "../../types/expense";

import {
    getExpenses,
    createExpense,
    updateExpense,
    deleteExpense,
} from "../../services/expenseService";

import "./ExpensesPage.css";

function ExpensesPage() {
    const [expenses, setExpenses] =
        useState<Expense[]>([]);

    const [loading, setLoading] =
        useState(true);

    const [error, setError] =
        useState("");

    const [editingId, setEditingId] =
        useState<string | null>(null);

    const [description, setDescription] =
        useState("");

    const [amount, setAmount] =
        useState("");

    const [expenseDate, setExpenseDate] =
        useState(
            new Date()
                .toISOString()
                .split("T")[0]
        );

    useEffect(() => {
        loadExpenses();
    }, []);

    async function loadExpenses() {
        try {
            const data =
                await getExpenses();

            setExpenses(data);
        }
        catch {
            setError(
                "Unable to load expenses."
            );
        }
        finally {
            setLoading(false);
        }
    }

    async function handleSubmit(
        event: React.FormEvent
    ) {
        event.preventDefault();

        setError("");

        try {
            const request: CreateExpenseRequest =
            {
                description,
                amount: Number(amount),
                expenseDate,
            };

            if (editingId) {
                await updateExpense(
                    editingId,
                    request
                );
            }
            else {
                await createExpense(
                    request
                );
            }

            clearForm();

            await loadExpenses();
        }
        catch (err) {
            console.error(err);

            setError(
                "Unable to save expense. Please verify the information entered."
            );
        }
    }

    function clearForm() {
        setEditingId(null);

        setDescription("");

        setAmount("");

        setExpenseDate(
            new Date()
                .toISOString()
                .split("T")[0]
        );
    }

    function handleEdit(
        expense: Expense
    ) {
        setEditingId(expense.id);

        setDescription(
            expense.description
        );

        setAmount(
            expense.amount.toString()
        );

        setExpenseDate(
            expense.expenseDate
                .split("T")[0]
        );

        window.scrollTo({
            top: 0,
            behavior: "smooth",
        });
    }

    async function handleDelete(
        id: string
    ) {
        if (
            !window.confirm(
                "Delete this expense?"
            )
        ) {
            return;
        }

        try {
            await deleteExpense(id);

            await loadExpenses();
        }
        catch {
            setError(
                "Unable to delete expense."
            );
        }
    }

    if (loading) {
        return (
            <Layout>
                <Navbar />
                <h2>Loading...</h2>
            </Layout>
        );
    }

    return (
        <Layout>
            <Navbar />

            <div
                className="dashboard-header"
            >
                <h1>
                    Welcome Back
                </h1>

                <p>
                    Manage your expenses efficiently
                </p>
            </div>

            <div className="stats-grid">

                <div className="stat-card">
                    <h3>
                        Total Expenses
                    </h3>

                    <span>
                        {expenses.length}
                    </span>
                </div>

                <div className="stat-card">
                    <h3>
                        Total Spent
                    </h3>

                    <span>
                        $
                        {
                            expenses
                                .reduce(
                                    (sum, e) =>
                                        sum + e.amount,
                                    0
                                )
                                .toFixed(2)
                        }
                    </span>
                </div>

            </div>

            <div className="page-grid">

                <div className="card">
                    <h2>
                        {
                            editingId
                                ? "Edit Expense"
                                : "Add Expense"
                        }
                    </h2>

                    <br />

                    {error && (
                        <div className="error-panel">
                            {error}
                        </div>
                    )}

                    <form
                        className="expense-form"
                        onSubmit={handleSubmit}
                    >
                        <input
                            type="text"
                            placeholder="Description"
                            value={description}
                            onChange={(e) =>
                                setDescription(
                                    e.target.value
                                )
                            }
                        />

                        <input
                            type="number"
                            step="0.01"
                            placeholder="Amount"
                            value={amount}
                            onChange={(e) =>
                                setAmount(
                                    e.target.value
                                )
                            }
                        />

                        <input
                            type="date"
                            value={expenseDate}
                            onChange={(e) =>
                                setExpenseDate(
                                    e.target.value
                                )
                            }
                        />

                        <button
                            type="submit"
                            className="primary-button"
                        >
                            {
                                editingId
                                    ? "Update Expense"
                                    : "Add Expense"
                            }
                        </button>
                    </form>
                </div>

                <div>
                    <h2>
                        My Expenses
                    </h2>

                    <br />

                    {expenses.length === 0 && (
                        <div className="card">
                            No expenses found.
                        </div>
                    )}

                    {expenses.map(expense => (
                        <div
                            key={expense.id}
                            className="expense-card"
                        >
                            <div className="expense-description">
                                {expense.description}
                            </div>

                            <div className="expense-amount">
                                $
                                {expense.amount.toFixed(
                                    2
                                )}
                            </div>

                            <div className="expense-date">
                                {new Date(
                                    expense.expenseDate
                                ).toLocaleDateString()}
                            </div>

                            <div className="expense-actions">
                                <button
                                    className="action-button edit-button"
                                    onClick={() =>
                                        handleEdit(expense)
                                    }
                                >
                                    Edit
                                </button>

                                <button
                                    className="action-button delete-button"
                                    onClick={() =>
                                        handleDelete(expense.id)
                                    }
                                >
                                    Delete
                                </button>
                            </div>
                        </div>
                    ))}
                </div>

            </div>
        </Layout>
    );
}

export default ExpensesPage;