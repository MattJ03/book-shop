<template>
    <nav class="nav-bar">
        <div class="main-headings">
            <span class="headings-text">My Listings</span>
        </div>
        <div class="buttons-wrapper">
            <button class="post-book" @click="moveToListBook">List book</button>
            <button class="auth-button" v-if="authStore.loggedIn" @click="logoutUser">Logout</button>
            <button class="auth-button" v-if="!authStore.loggedIn" @click="moveToLogin">Login</button>
        </div>
    </nav>

</template>
<script setup>
import { ref, reactive, computed, onMounted } from 'vue';
import router from '../router/index';
import { useAuthStore } from '../stores/AuthStore';
import { useBookStore } from '../stores/BookStore';

const loading = ref(false);
const error = ref(null);
const authStore = useAuthStore();
const bookStore = useBookStore();
const moveToListBook = async () => {
    loading.value = true;
    try {
    await router.push({
        name: 'list book',
    });
  } catch(err) {
    error.value = err.response?.data?.message || 'failed to move to list book screen';
  } finally {
    loading.value = false;
  }
}

const logoutUser = async () => {
    loading.value = true;
    try {
        await authStore.logout();
        await router.push({
            name: 'login',
        });
    } catch(err) {
        error.value = err;
    } finally {
        loading.value = false;
    }
}

const moveToLogin = async () => {
    loading.value = true;
    try {
        await router.push({
            name: 'login',
        });
    } catch(err) {
        error.value = err;
    } finally {
        loading.value = false;
    }
}

const moveToMyListings = async () => {
    loading.value = true;
    try {
        await router.push({
            name: 'my listings',
        });
    } catch(err) {
        error.value = err;
    } finally {
        loading.value = false;
    }
}

onMounted(async () => {
    await authStore.me();
    await bookStore.myListings();
})
</script>
<style scoped>
.nav-bar {
    display: flex;
    position: absolute;
    flex-direction: row;
    width: 100%;
    top: 0;
    left: 0;
    justify-content: right;
    height: 8dvh;
    background-color: #8F7258;;
}
.buttons-wrapper {
    display: flex;
    align-items: center;
    gap: 12px;
    padding-right: 18px;
}
.post-book {
    height: 50px;
    border-radius: 22px;
    border: none;
    background-color: #0000ff;
    padding: 3px 12px;
    font-size: 14px;
    color: #ffffff;
}
.post-book:hover {
    background-color: #0000dd;
    cursor: pointer;
}
.auth-button {
    height: 50px;
    border-radius: 22px;
    border: none;
    background-color: #ffffff;
    padding: 3px 12px;
    font-size: 14px;
    color: #0000ff;
}
.main-headings {
    display: flex;
    width: 100%;
    justify-content: center;
    align-items: center;
}
.headings-text {
    color: #ffffff;
    border-bottom: 1px solid #ffffff;
}
.headings-text:hover {
    color: #a9a9a9;
    cursor: pointer;
}
</style>