import Register from "../screens/Register.vue";
import { createWebHistory } from "vue-router";

const routes = [
    { path: '/register', component: Register, name: 'register' },
];

export const router = {
    routes,
    createWebHistory,
};
