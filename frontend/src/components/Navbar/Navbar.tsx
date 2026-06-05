import { useNavigate } from "react-router-dom";

import "./Navbar.css";

function Navbar() {
  const navigate = useNavigate();

  function logout() {
    localStorage.removeItem("token");

    navigate("/login");
  }

  return (
    <nav className="navbar">
      <h1>
        Expense Tracker
      </h1>

      <button onClick={logout}>
        Logout
      </button>
    </nav>
  );
}

export default Navbar;