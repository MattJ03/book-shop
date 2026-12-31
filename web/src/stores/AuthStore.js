import { ref, reactive, computed } from 'vue';
import { defineStore } from 'pinia';
import api from '../axios';

export const useAuthStore = defineStore('users', () =>  {
    const loading = ref(false);
    const error = ref(null);
    const user = ref(null);
    const token = ref(localStorage.getItem('token'));
    const loggedIn = computed(() => !!token.value);

    async function registerUser(payload) {
         loading.value = true;
         try {
            const res = await api.post('register', payload);
            user.value = res.data.user;
         } catch(err) {
            error.value = err.response?.data?.message || 'failed to register user';
         } finally {
            loading.value = false;
         }
    }

    async function loginUser(payload) {
        loading.value = true;
        try {
            const res = await api.post('login', payload);
            user.value = res.data.user;
            token.value = res.data.accessToken;
            localStorage.setItem('token', token.value);
        } catch(err) {
            error.value = err.response?.data?.message || 'failed to login user';
            throw err;
        } finally {
            loading.value = false;
        }
    }

    async function me() {
        loading.value = true;
        try {
            const res = await api.get('me');
            user.value = res.data.user;
        } catch(err) {
            error.value = err.ressponse?.data?.message || 'failed to get current users info';
        } finally {
            loading.value = false;
        }
    }

    async function logout() {
        loading.value = true;
        try {
            localStorage.removeItem('token');
        } catch(err) {
            error.value = err;
        } finally {
            loading.value = false;
        }
    }
  
    return {
    loading,
    error,
    user,
    loggedIn,
    registerUser,
    loginUser,
    me,
    logout,
    };
  
});