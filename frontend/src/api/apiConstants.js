// Base URL for your backend API
export const BASE_URL = "http://localhost:5206/api";

// User endpoints
export const USER_CREATE = `${BASE_URL}/user/create`;
export const USER_LOGIN = `${BASE_URL}/user/login`;
export const USER_LOGOUT = `${BASE_URL}/user/logout`;
export const USER_PROFILE = `${BASE_URL}/user/profile`;

// Book endpoints
export const BOOK_ADD = `${BASE_URL}/book/add`;
export const BOOK_UPDATE = (id) => `${BASE_URL}/book/update/${id}`;
export const BOOK_DELETE = (id) => `${BASE_URL}/book/delete/${id}`;
export const BOOK_MYBOOKS = `${BASE_URL}/book/mybooks`;
export const BOOK_ALL = `${BASE_URL}/book/all`;
export const SEARCH_BOOK = `${BASE_URL}/book/search`;