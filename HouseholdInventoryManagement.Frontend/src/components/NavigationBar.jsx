import { Link } from 'react-router-dom'
import ItemsPage from '../pages/ItemsPage'

const NavigationBar = () => {
  return (
    <nav className='bg-green-700 border-gray-500'>
        <div className='flex'>
            <Link className='flex-1'>main icon</Link>
            <div className='py-2.5'>
                <Link className='rounded-2xl px-2 py-1 m-1 bg-green-950 text-3xl text-white'>Inventory</Link>
                <Link className='rounded-2xl px-2 py-1 m-1 bg-green-950 text-3xl text-white'
                    to='/items'>Items</Link>
                <Link className='rounded-2xl px-2 py-1 m-1 bg-green-950 text-3xl text-white'
                    to='/locations'>Locations</Link>
            </div>
        </div>
    </nav>
  )
}

export default NavigationBar