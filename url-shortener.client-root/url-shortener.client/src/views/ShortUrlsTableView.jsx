import { useState, useEffect } from 'react';
import './styles/ShortUrlsTable.css';
import { Link, useNavigate } from 'react-router-dom';
import {isAuthenticated} from '../components/auth.jsx';
import { getUserNameFromToken } from '../components/getUserNameFromToken.jsx';

function ShortUrlsTableView() {

  const[urlsTable, setUrlsTable] = useState();

  const [urlInput, setUrlInput] = useState('');
  const [message, setMessage] = useState('');

  let [user_name, setUser_name] = useState('');

  const navigate = useNavigate();

  useEffect(() => {
    fetch('https://localhost:7033/api/ShortUrl').then(response => response.json().then(json => setUrlsTable(json)))
  }, [])

  useEffect(() => {
  setUser_name(getUserNameFromToken());
  }, [])

    const fetchUrls = async () => {
      const response = await fetch('https://localhost:7033/api/ShortUrl');
      const json = await response.json();
      setUrlsTable(json); 
    };

    useEffect(() => {
    fetchUrls();
    }, []);

  const handleSubmit = async (event) => {
    event.preventDefault();
  
    const data = { "originalUrl": urlInput, "createdBy": user_name };

    if (urlInput && urlInput.trim() !== "") {
      try {
        const response = await fetch('https://localhost:7033/api/ShortUrl', {
          method: 'POST',
          headers: {
            'Content-Type': 'application/json'
          },
          body: JSON.stringify(data)
        });

        if (!response.ok) {
          throw new Error('Something went wrong');
        }

        const result = await response.json();
        await fetchUrls();
        setMessage('Url successfully added!');
        console.log(result);
      } catch (error) {
        setMessage('Error posting data');
        console.error('Error:', error);
      }
    } 
  };

  return (
    <div className='app'>
      <div className='inputUrlTxt'>
        Shorten your link
      </div>

      <input type='text' className='input' value={urlInput}
            onChange={(e) => setUrlInput(e.target.value)} required>
      </input>

      <button className='shortenBut' type='submit' onClick={handleSubmit}>
        Shorten
      </button>

        {isAuthenticated() ? (urlsTable ? <footer className='tableContainer'>
        <table>
          <thead>
            <tr>
              <th>Id</th>
              <th>Original url</th>
              <th>Short url</th>
              <th>Created data</th>
              <th>Created by</th> 
              <th>Url info</th>
            </tr>
          </thead>
          <tbody>
            {urlsTable.map(url => <tr key={url.id}>
              <td>{url.id}</td>
              <td>{url.originalUrl}</td>
              <td>{url.shortCode}</td>
              <td>{url.createdData}</td>
              <td>{url.createdBy}</td>
              <td><Link to= {`/urlInfo/${url.id}`}>Details</Link></td>
            </tr>)}
          </tbody>
        </table>
      </footer> : <p>loading...</p>) : null}
    </div>
  )
}

export default ShortUrlsTableView;
