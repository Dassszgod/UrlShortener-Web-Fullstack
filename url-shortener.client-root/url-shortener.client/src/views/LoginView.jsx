import { useState, useEffect } from "react";
import { useNavigate } from 'react-router-dom';
import './styles/Register.css';
import {isAuthenticated} from '../components/auth.jsx';
import axios from 'axios';

function LoginView() {

    const [user_name, setUser_name] = useState('');
    const [password, setPassword] = useState('');
    const navigate = useNavigate();

    useEffect(() => {
    }, [])

    const loginClick = async () =>
    {
        try{
            const response = await axios.post('https://localhost:7033/api/Auth/login', {
                userName: user_name,
                password: password
            });

            localStorage.setItem("token", response.data.token);

            isAuthenticated(true);

            alert('Logined successfuly');
            navigate('/urlsTable'); 
        }
        catch (error){
            if(error.response?.data === "User not found")
                alert('User not found');
            if(error.response?.data === "Invalid credentials")
                alert('Wrong password');
            console.log(error)
        }
    }

    return (
        <div>
            <div className="formContainer">
                <p className='p'>Name</p>
                <input type='text' className='input' value={user_name} 
                        onChange={(e) => setUser_name(e.target.value)} required>
                </input>

                <p className='p'>Password</p>
                <input type='password' className='input' value={password} 
                        onChange={(e) => setPassword(e.target.value)} required>
                </input>                   
                <button className='submitBut' type='submit' onClick={() => {loginClick()}}>
                    Login
                </button>
            </div>
        </div>
    )
}

export default LoginView;