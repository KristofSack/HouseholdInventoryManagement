import { Link } from 'react-router-dom'
import ItemsList from '../../components/Items/ItemsList'

const ItemsPage = () => {
  return (
    <div>
        <div className='grid grid-cols-3'>
          <Link to='/add-item'
          className='bg bg-green-700 rounded-2xl hover:bg-green-800 
                    text-center text-3xl text-white 
                    px-10 py-5 
                    m-2'>
            Add new item
          </Link>
        </div>
        <ItemsList/>
    </div>
  )
}

export default ItemsPage