import { useState, useEffect } from 'react';
import ShortUrlsTableView from './views/ShortUrlsTableView';
import Layout from './components/Layout';
import { BrowserRouter, Routes, Route } from 'react-router-dom';
import ShortUrlInfoView from './views/ShortUrlInfoView';
import RegisterView from './views/RegisterView';
import LoginView from './views/LoginView';

function App() {
  return (
      <BrowserRouter>
        <Routes>
            <Route path="/" element={<Layout />}>
              <Route index element={<ShortUrlsTableView />} />
              <Route path="/urlsTable" element={<ShortUrlsTableView />} />
              <Route path="/urlInfo/:id" element={<ShortUrlInfoView />} />
            </Route>
            <Route path="/register" element={<RegisterView />} />
            <Route path="/login" element={<LoginView />} />
        </Routes>
    </BrowserRouter>
  )
}

export default App
