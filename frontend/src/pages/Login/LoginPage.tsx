import { useState } from "react";

import {
    useNavigate,
    Link,
} from "react-router-dom";

import { login }
    from "../../services/authService";

import "./LoginPage.css";

function LoginPage() {
    const navigate = useNavigate();

    const [email, setEmail] =
        useState("");

    const [password, setPassword] =
        useState("");

    const [error, setError] =
        useState("");

    async function handleSubmit(
        event:
            React.FormEvent<HTMLFormElement>
    ) {
        event.preventDefault();

        try {
            const result =
                await login({
                    email,
                    password,
                });

            localStorage.setItem(
                "token",
                result.token
            );

            navigate("/expenses");
        } catch {
            setError(
                "Invalid email or password."
            );
        }
    }

    return (
        <div className="login-page">
            <div className="login-card">
                <div className="login-header">
                    <h1>
                        Expense Tracker
                    </h1>

                    <p>
                        Track and manage your expenses
                    </p>
                </div>

                {error && (
                    <p className="error-message">
                        {error}
                    </p>
                )}

                <form
                    className="login-form"
                    onSubmit={handleSubmit}
                >
                    <input
                        type="email"
                        placeholder="Email"
                        value={email}
                        onChange={(e) =>
                            setEmail(
                                e.target.value
                            )
                        }
                    />

                    <input
                        type="password"
                        placeholder="Password"
                        value={password}
                        onChange={(e) =>
                            setPassword(
                                e.target.value
                            )
                        }
                    />

                    <button type="submit">
                        Login
                    </button>
                </form>

                <br />

                <Link to="/register">
                    Create account
                </Link>
            </div>
        </div>
    );
}

export default LoginPage;