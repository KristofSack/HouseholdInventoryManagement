import {Route, createBrowserRouter, createRoutesFromElements, RouterProvider} from 'react-router-dom'
import MainLayout from './layouts/MainLayout'
import ItemsPage from './pages/ItemsPage'
import LocationsPage from './pages/LocationsPage';

const router = createBrowserRouter(
  createRoutesFromElements(
  <Route path='/' element={<MainLayout/>}>
    <Route path='items' element={<ItemsPage/>}/>
    <Route path='locations' element={<LocationsPage/>}/>
  </Route>
  )
);


const App = () => {
  return <RouterProvider router={router}/>
}

export default App