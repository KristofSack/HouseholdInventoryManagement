import {Route, createBrowserRouter, createRoutesFromElements, RouterProvider} from 'react-router-dom'
import MainLayout from './layouts/MainLayout'
import ItemsPage from './pages/Items/ItemsPage'
import LocationsPage from './pages/Locations/LocationsPage';
import EditItemPage from './pages/Items/EditItemPage';
import AddItemPage from './pages/Items/AddItemPage';

const router = createBrowserRouter(
  createRoutesFromElements(
  <Route path='/' element={<MainLayout/>}>
    <Route path='items' element={<ItemsPage/>}/>
    <Route path="edit-item/:itemId" element={<EditItemPage />} />
    <Route path="add-item" element={<AddItemPage />} />
    <Route path='locations' element={<LocationsPage/>}/>
  </Route>
  )
);


const App = () => {
  return <RouterProvider router={router}/>
}

export default App