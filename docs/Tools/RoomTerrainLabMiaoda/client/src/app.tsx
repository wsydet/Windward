import React from 'react';
import { Route, Routes } from 'react-router-dom';
import TerrainStudio from './pages/terrain-studio';
export default function RoutesComponent(){return <Routes><Route index element={<TerrainStudio/>}/><Route path="*" element={<TerrainStudio/>}/></Routes>}
