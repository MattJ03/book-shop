import { createRouter, createWebHistory } from "vue-router";
import Register from "../screens/Register.vue";
import Login from '../screens/Login.vue';
import Home from '../screens/Home.vue';
import ListBook from "../screens/ListBook.vue";
import MyListings from "../screens/MyListings.vue";

const routes = [
    { path: '/register', component: Register, name: 'register' },
    { path: '/login', component: Login, name: 'login' },
    { path: '/home', component: Home, name: 'home' },
    { path: '/listBook', component: ListBook, name: 'list book' },
    { path: '/mylistings', component: MyListings, name: 'my listings' },
];

 const router = createRouter({
     history: createWebHistory(),
    routes,
});

export default router;