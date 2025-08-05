import { Outlet, Link } from 'react-router-dom';
import './styles/Layout.css';
import {isAuthenticated} from './auth.jsx';
import { getUserNameFromToken } from "./getUserNameFromToken.jsx";
import { useState, useEffect } from 'react';
import axios from 'axios';


function Layout() {

  let [user_name, setUser_name] = useState('');

  useEffect(() => {
    setUser_name(getUserNameFromToken());
  }, [])

  return (
    <div className='layoutContainer'>
        <h1>Url shortener</h1>
          <nav>
            <ul>
              <li><Link to="/">Short Urls Table</Link></li>
              <li><Link to="/register">Register</Link></li>
              <li><Link to="/login">Login</Link></li>
            </ul>
          </nav>
          {isAuthenticated() ? (
            <div>
              <p>Welcome, {user_name}</p>
            </div>
          ) : (
            <p>Not logined</p>
          )}
      <main>
        <Outlet />
      </main>
    </div>
  );
}

export default Layout;
