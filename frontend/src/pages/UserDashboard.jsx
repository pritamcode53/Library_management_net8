import React, { useState, useEffect } from "react";
import axios from "axios";
import ItemListAdmin from "../components/ItemListAdmin";
import { useNavigate } from "react-router-dom";
import {
  USER_PROFILE,
  USER_LOGOUT,
  BOOK_MYBOOKS,
  BOOK_ADD,
  BOOK_UPDATE,
  BOOK_DELETE,
} from "../api/apiConstants";

const UserDashboard = () => {
  const navigate = useNavigate();
  const [books, setBooks] = useState([]);
  const [showForm, setShowForm] = useState(false);
  const [editingBookId, setEditingBookId] = useState(null);
  const [formData, setFormData] = useState({
    title: "",
    author: "",
    publishedYear: "",
    coverImageFile: null,
  });
  const [user, setUser] = useState(null);

  const fetchUser = async () => {
    try {
      const res = await axios.get(USER_PROFILE, { withCredentials: true });
      setUser(res.data);
    } catch (err) {
      console.error("Failed to fetch user:", err);
      setUser(null);
    }
  };

  const fetchBooks = async () => {
    try {
      const res = await axios.get(BOOK_MYBOOKS, { withCredentials: true });
      setBooks(res.data);
    } catch (err) {
      console.error(err);
    }
  };

  useEffect(() => {
    fetchUser();
    fetchBooks();
  }, []);

  const handleChange = (e) => {
    setFormData({ ...formData, [e.target.name]: e.target.value });
  };

  const handleFileChange = (e) => {
    setFormData({ ...formData, coverImageFile: e.target.files[0] });
  };

  const handleAddBook = async (e) => {
    e.preventDefault();
    try {
      const data = new FormData();
      data.append("title", formData.title);
      data.append("author", formData.author);
      data.append("publishedYear", formData.publishedYear);
      if (formData.coverImageFile) data.append("coverImage", formData.coverImageFile);

      if (editingBookId) {
        await axios.put(BOOK_UPDATE(editingBookId), data, {
          withCredentials: true,
          headers: { "Content-Type": "multipart/form-data" },
        });
      } else {
        await axios.post(BOOK_ADD, data, {
          withCredentials: true,
          headers: { "Content-Type": "multipart/form-data" },
        });
      }

      setFormData({ title: "", author: "", publishedYear: "", coverImageFile: null });
      setEditingBookId(null);
      setShowForm(false);
      fetchBooks();
    } catch (err) {
      console.error(err);
    }
  };

  const handleEditBook = (book) => {
    setFormData({
      title: book.title,
      author: book.author,
      publishedYear: book.publishedYear,
      coverImageFile: null,
    });
    setEditingBookId(book.id);
    setShowForm(true);
  };

  const handleDeleteBook = async (id) => {
    if (!window.confirm("Are you sure you want to delete this book?")) return;
    try {
      await axios.delete(BOOK_DELETE(id), { withCredentials: true });
      fetchBooks();
    } catch (err) {
      console.error(err);
    }
  };

  const handleLogout = async () => {
    try {
      await axios.post(USER_LOGOUT, {}, { withCredentials: true });
      setUser(null);
      navigate("/");
    } catch (err) {
      console.error(err);
      alert("Error logging out");
    }
  };

  if (!user) {
    return <p className="p-8 text-xl">Please log in to access the dashboard.</p>;
  }

  return (
    <div className="p-8 bg-gray-100 min-h-screen">
      <div className="flex justify-between items-center mb-6">
        <h1 className="text-3xl font-bold">Welcome, {user.name}!</h1>
        <button
          onClick={handleLogout}
          className="px-4 py-2 bg-red-500 text-white rounded hover:bg-red-600 transition"
        >
          Log Out
        </button>
      </div>

      <button
        onClick={() => setShowForm(!showForm)}
        className="mb-6 px-6 py-2 bg-blue-600 text-white rounded hover:bg-blue-700 transition"
      >
        {editingBookId ? "Edit Book" : "+ Add Book"}
      </button>

      {showForm && (
        <form onSubmit={handleAddBook} className="mb-6 bg-white p-4 rounded shadow space-y-4">
          <input
            type="text"
            name="title"
            placeholder="Title"
            value={formData.title}
            onChange={handleChange}
            required
            className="w-full px-3 py-2 border rounded"
          />
          <input
            type="text"
            name="author"
            placeholder="Author"
            value={formData.author}
            onChange={handleChange}
            required
            className="w-full px-3 py-2 border rounded"
          />
          <input
            type="number"
            name="publishedYear"
            placeholder="Published Year"
            value={formData.publishedYear}
            onChange={handleChange}
            required
            className="w-full px-3 py-2 border rounded"
          />
          <input
            type="file"
            accept="image/*"
            onChange={handleFileChange}
            className="w-full"
          />
          <button
            type="submit"
            className="px-4 py-2 bg-green-600 text-white rounded hover:bg-green-700 transition"
          >
            {editingBookId ? "Update Book" : "Add Book"}
          </button>
        </form>
      )}

      <ItemListAdmin
        items={books}
        onEdit={handleEditBook}
        onDelete={handleDeleteBook}
      />
    </div>
  );
};

export default UserDashboard;
