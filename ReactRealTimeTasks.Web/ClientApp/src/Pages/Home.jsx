import React, { useEffect, useRef, useState } from 'react';
import 'bootstrap/dist/css/bootstrap.min.css';
import './Home.css';
import { HubConnectionBuilder } from '@microsoft/signalr';
import { useAuth } from "../AuthContext";

const Home = () => {
    const connectionRef = new useRef(null);

    const [taskItems, setTaskItems] = useState([]);
    const [taskTitle, setTaskTitle] = useState('');
    const { user } = useAuth();

    const onAddClick = async () => {
        if (!taskTitle.trim()) return;

        try {
            await connectionRef.current.invoke('NewTaskItem', { title: taskTitle });
            setTaskTitle('');
        } catch (err) {
            console.error('Failed to add task:', err);
        }
    }

    const onReserveClick = (id) => {
        connectionRef.current.invoke('reserveTask', { taskId: id });
    }

    const onCompleteClick = (id) => {
        connectionRef.current.invoke('completeTask', { taskId: id });
    }

    useEffect(() => {
        const connectToHub = async () => {
            const connection = new HubConnectionBuilder().withUrl("/api/taskhub").build();
            await connection.start();
            connectionRef.current = connection;

            connectionRef.current.invoke('login');

            connection.on("currentTasks", tasks => {
                setTaskItems(tasks);
            })

            connection.on("newTask", task => {
                setTaskItems(taskItems => [...taskItems, task]);
            })
        }

        connectToHub();

    }, [])

    return (
        <div className="container mt-5">
            <div className="row mb-4">
                <div className="col-md-10">
                    <input type="text" className="form-control" placeholder="Task Title" value={taskTitle} onChange={e => setTaskTitle(e.target.value)}></input>
                </div>
                <div className="col-md-2">
                    <button className="btn btn-primary w-100" onClick={onAddClick}>
                        Add Task
                    </button>
                </div>
            </div>
            <table className="table table-striped table-bordered">
                <thead>
                    <tr>
                        <th>Title</th>
                        <th>Status</th>
                    </tr>
                </thead>
                <tbody>
                    {taskItems.map(t => (
                        <tr key={t.id}>
                            <td>{t.title}</td>
                            <td>
                                {!t.handledBy &&
                                    <button onClick={() => onReserveClick(t.id)} className="btn btn-dark">
                                        I'm doing this one!
                                    </button>}
                                {t.handledBy === user.id &&
                                    < button onClick={() => onCompleteClick(t.id)} className='btn btn-success'>
                                        I'm done!
                                    </button>}
                                {t.handledBy && t.handledBy !== user.id &&
                                    < button disabled className='btn btn-warning'>
                                        {t.user.firstName} {t.user.lastName} is doing this one
                                    </button>}
                            </td>
                        </tr>
                    ))}
                </tbody>
            </table>
        </div >
    );
};

export default Home;