import { Route, Routes } from 'react-router-dom';
import Layout from './components/Layout';
import Home from './Pages/Home';
import Signup from './Pages/Signup';
import Login from './Pages/Login';
import Logout from './Pages/Logout';
import AuthProvider from './AuthContext';
import Authorize from './components/Authorize';

const App = () => {
    return (
        <AuthProvider>
            <Layout>
                <Routes>
                    <Route path='/' element={<Authorize><Home /> </Authorize>} />
                    <Route path='/signup' element={<Signup />} />
                    <Route path='/login' element={<Login />} />
                    <Route path='/logout' element={<Authorize><Logout /></Authorize>} />
                </Routes>
            </Layout>
        </AuthProvider>
    );
};

export default App;
