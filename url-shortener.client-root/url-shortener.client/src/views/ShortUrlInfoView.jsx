import React from "react";
import { useState, useEffect } from "react";
import { useParams } from 'react-router-dom';
import './styles/ShortUrlInfo.css';

function ShortUrlInfoView() {

    const { id } = useParams();

    const[urlInfo, setUrlInfo] = useState();

    useEffect(() => {
    fetch(`https://localhost:7033/api/ShortUrl/${id}`).then(response => response.json().then(json => setUrlInfo(json)))
    }, [])

    return (
        <div className="cont">
            {urlInfo && (
            <div className="detailsContainer">
                <h1>Url Details</h1>
                <p>Urls id: {id}</p>
                <p>Full url: {urlInfo.originalUrl}</p>
                <p>Shortened url: {urlInfo.shortCode}</p>
                <p>Created data: {urlInfo.createdData}</p>
                <p>Created by: {urlInfo.createdBy}</p>
            </div>
            )}
        </div>
    )
}

export default ShortUrlInfoView;
