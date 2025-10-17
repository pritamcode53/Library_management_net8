import React, { useState, useEffect } from "react";
import axios from "axios";
import { useNavigate } from "react-router-dom";
import {
  USER_CREATE,
  USER_LOGIN,
  USER_LOGOUT,
  USER_PROFILE,
} from "../api/apiConstants"; // import your API constants

const Header = () => {
  const navigate = useNavigate();
  const [isOpen, setIsOpen] = useState(false);
  const [isLoggedIn, setIsLoggedIn] = useState(false);
  const [userName, setUserName] = useState(""); // store logged-in user's name
  const [isLoginMode, setIsLoginMode] = useState(false);
  const [formData, setFormData] = useState({
    name: "",
    email: "",
    password: "",
  });

  // Check login status on mount
  useEffect(() => {
    const checkLogin = async () => {
      try {
        const response = await axios.get(USER_PROFILE, { withCredentials: true });
        setUserName(response.data.name);
        setIsLoggedIn(true);
      } catch (error) {
        setIsLoggedIn(false);
      }
    };
    checkLogin();
  }, []);

  const toggleModal = () => {
    setIsOpen(!isOpen);
    setIsLoginMode(false);
  };

  const handleChange = (e) => {
    setFormData({ ...formData, [e.target.name]: e.target.value });
  };

  // Sign Up
  const handleSignUp = async (e) => {
    e.preventDefault();
    try {
      const response = await axios.post(USER_CREATE, formData, {
        headers: { "Content-Type": "application/json" },
        withCredentials: true,
      });
      setUserName(response.data.name);
      setIsLoggedIn(true);
      navigate("/dashboard");
      setIsOpen(false);
      setFormData({ name: "", email: "", password: "" });
    } catch (error) {
      console.error(error);
      alert(error.response?.data.message || "Error creating user");
    }
  };

  // Login
  const handleLogin = async (e) => {
    e.preventDefault();
    try {
      const response = await axios.post(
        USER_LOGIN,
        { email: formData.email, password: formData.password },
        { headers: { "Content-Type": "application/json" }, withCredentials: true }
      );
      setUserName(response.data.name);
      setIsLoggedIn(true);
      setIsOpen(false);
      navigate("/dashboard");
      setFormData({ name: "", email: "", password: "" });
    } catch (error) {
      console.error(error);
      alert(error.response?.data.message || "Error logging in");
    }
  };

  // Logout
  const handleLogout = async () => {
    try {
      await axios.post(USER_LOGOUT, {}, { withCredentials: true });
      setIsLoggedIn(false);
      setUserName("");
      navigate("/"); // redirect to home after logout
    } catch (error) {
      console.error(error);
      alert("Error logging out");
    }
  };

  return (
    <header className="w-full flex justify-end p-4 bg-blue-600 relative">
      {/* Conditional rendering */}
      {!isLoggedIn ? (
        <button
          onClick={toggleModal}
          className="px-4 py-2 bg-white text-blue-600 font-semibold rounded hover:bg-gray-100 transition"
        >
          Sign Up / Sign In
        </button>
      ) : (
        <div className="flex items-center gap-4">
          <span className="text-white font-semibold">Welcome, {userName}</span>
          <button
            onClick={() => navigate("/dashboard")}
            className="px-4 py-2 bg-white text-blue-600 font-semibold rounded hover:bg-gray-100 transition"
          >
            Dashboard
          </button>
          <button
            onClick={handleLogout}
            className="px-4 py-2 bg-red-500 text-white font-semibold rounded hover:bg-red-600 transition"
          >
            Log Out
          </button>
        </div>
      )}

      {/* Modal */}
      {isOpen && !isLoggedIn && (
        <div className="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center z-50">
          <div className="bg-white rounded-lg w-96 p-6 relative">
            <button
              onClick={toggleModal}
              className="absolute top-2 right-2 text-gray-500 hover:text-gray-800 font-bold"
            >
              &times;
            </button>

            <h2 className="text-xl font-bold mb-4">
              {isLoginMode ? "Login" : "Sign Up"}
            </h2>

            <form
              onSubmit={isLoginMode ? handleLogin : handleSignUp}
              className="space-y-4"
            >
              {!isLoginMode && (
                <div>
                  <label className="block mb-1 font-semibold">Name</label>
                  <input
                    type="text"
                    name="name"
                    value={formData.name}
                    onChange={handleChange}
                    required
                    className="w-full px-3 py-2 border rounded focus:outline-none focus:ring-2 focus:ring-blue-500"
                  />
                </div>
              )}
              <div>
                <label className="block mb-1 font-semibold">Email</label>
                <input
                  type="email"
                  name="email"
                  value={formData.email}
                  onChange={handleChange}
                  required
                  className="w-full px-3 py-2 border rounded focus:outline-none focus:ring-2 focus:ring-blue-500"
                />
              </div>
              <div>
                <label className="block mb-1 font-semibold">Password</label>
                <input
                  type="password"
                  name="password"
                  value={formData.password}
                  onChange={handleChange}
                  required
                  className="w-full px-3 py-2 border rounded focus:outline-none focus:ring-2 focus:ring-blue-500"
                />
              </div>
              <button
                type="submit"
                className="w-full px-4 py-2 bg-blue-600 text-white font-bold rounded hover:bg-blue-700 transition"
              >
                {isLoginMode ? "Login" : "Sign Up"}
              </button>
            </form>

            <p className="mt-4 text-center text-gray-600">
              {isLoginMode ? "Don't have an account?" : "Already have an account?"}{" "}
              <button
                onClick={() => setIsLoginMode(!isLoginMode)}
                className="text-blue-600 font-semibold underline"
              >
                {isLoginMode ? "Sign Up" : "Login"}
              </button>
            </p>
          </div>
        </div>
      )}
    </header>
  );
};

export default Header;
