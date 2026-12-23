import React from 'react'

const Item = ({ item }) => {
  return (
    <div>
        <h1 className='text-xl font-bold'>Item name:</h1>
        <h2>{ item.name }</h2>
        <h1>Item id:</h1>
        <h2>{ item.id } </h2>
    </div>
  )
}

export default Item