import React, { useState, useEffect } from 'react'

function TodoForm() {
    const [title, setTitle] = useState('')
    const [description, setDescription] = useState('')
    const [isCompleted, setIsCompleted] = useState(false)




    const createTodo = async () => {
        const createTodo = await fetch('https://localhost:7017/api/Todo', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify({
                title,
                description,
                isCompleted
            }),
        })


        console.log(createTodo)
        setTod(data)
    }

    const [tod, setTod] = useState([])

    const fetchAllTodos = async () => {
        const response = await fetch('https://localhost:7017/api/Todo')
        const data = await response.json()
        setTod(data)
    }


    useEffect(() => {
        fetchAllTodos();
    }, [])

    const deleteTodo = async (id) => {
        const response = await fetch(`https://localhost:7017/api/Todo/${id}`, {
            method: 'DELETE',
            headers: {
                'Content-Type': 'application/json',
            }
        })
    }

    return (
        <>
            <div className='container bg-warning p-5 rounded w-50'>
                <h1 className='text-center text-info'>Todo List</h1>
                <form onSubmit={createTodo}>
                    {/* Title */}
                    <div className="form-group mb-3">
                        <label htmlFor="TaskInput">Title </label>
                        <input
                            type="text"
                            className="form-control"
                            id="TaskInput"
                            placeholder="Enter Title"
                            value={title}
                            onChange={(e) => setTitle(e.target.value)}
                        />
                    </div>

                    {/* Description */}
                    <div className="form-group mb-3">
                        <label htmlFor="DescriptionInput">Description </label>
                        <textarea

                            className="form-control"
                            id="DescriptionInput"
                            placeholder="Enter Description"
                            value={description}
                            onChange={(e) => setDescription(e.target.value)}
                        />
                    </div>

                    {/* Completed */}
                    <div className="form-group mb-3 d-flex align-items-center gap-2">
                        <input
                            type="checkbox"
                            id="CompletedCheckbox"
                            checked={isCompleted}
                            onChange={(e) => setIsCompleted(e.target.checked)}
                        />
                        <label htmlFor="CompletedCheckbox">Mark as Completed</label>
                    </div>

                    <button type="submit" className="btn btn-primary mt-2">Submit</button>
                </form>


                <div className='Todo-Items p-4 mt-4 bg-info rounded'>
                    <h4 className='text-white text-center'>Todo Tasks</h4>
                    <ul className='p-4 '>
                        {tod.map(todo => (
                            <li key={todo.id} className='list-group-item my-3  py-3 px-4 rounded bg-white'>

                                <h4 className='text-warning'> {todo.title}</h4>
                                <p>{todo.description}</p>
                                {todo.isCompleted}

                                <button className='btn btn-success'><i class="bi bi-check-circle"></i></button>
                                <button className='btn btn-primary'><i class="bi bi-pencil-square"></i></button>
                                <button className='btn btn-danger' onClick={() => deleteTodo(todo.id)}><i class="bi bi-trash"></i></button>
                            </li>
                        ))}
                    </ul>

                </div>
            </div>
        </>
    )
}

export default TodoForm