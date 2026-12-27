<template>
    <div class="container">
        <form class="login-card" @submit.prevent="login">
            <h2 class="login-header">Login</h2>
            <div class="user-details">
                <div class="field">
                    <span class="field-title">Email</span>
                    <input type="email" v-model="formDetails.email" class="email-input"
                </div>
                <div class="field">
                    <span class="field-title">Password</span>
                    <input type="password" v-model="formDetails.password" class="email-input"/>
                </div>
                <div class="buttons-wrapper">
                    <button class="login-btn">Login</button>
                    <button class="create-account-btn" @click="moveToRegister">Create account</button>
                </div>
            </div>
        </form>
    </div>

</template>
<script setup>
import { ref, reactive, computed } from 'vue';
import { useAuthStore  } from '@/stores/AuthStore';
import router from '../router/index';



const loading = ref(false);
const error = ref(null);

const authStore = useAuthStore();
const formDetails = reactive({
    email: '',
    password: '',
});
const errors = reactive({
    email: '',
    password: '',
});

function validate() {
    let valid = true;

    errors.email = formDetails.email ? '' : 'provide an email';
    errors.password = formDetails.password ? '' : 'password missing';

    if(!formDetails.email || !formDetails.password) {
        valid = false;
    }

    return valid;
}

const login = async () => {
    if(!validate()) {
        console.log('invalid');
        return;
    }
    loading.value = true;
    try {
        await authStore.loginUser(formDetails);
        await router.push({
            name: 'home',
        });
    } catch(err) {
        error.value = err.response?.data?.message || 'failed to login user';
    } finally {
        loading.value = false;
    }
}

const moveToRegister = async () => {
    loading.value = true;
    try {
        await router.push({
            name: 'register',
        });
    } catch (err) {
        error.value;ue = err.response?.data?.message || 'failed to move to Register';
    }
    loading.value = false;
};
</script>
<style scoped>
.container {
    display: flex;
    flex-direction: column;
    width: 100%;
}
.login-card {
    display: flex;
    flex-direction: column;
    background-color: #8F7258;
    margin: auto;
    margin-top: 80px;
    width: 40%;
    color: #ffffff;
    border-radius: 10px;
    padding-bottom: 24px;
}
.login-header {
    margin-left: auto;
    margin-right: auto;
}
.user-details {
    display: flex;
    margin-top: 60px;
    gap: 35px;
    font-size: 20px;
    flex-direction: column;

}
.field {
    display: flex;
    flex-direction: column;
    margin-left: 12px;
    gap: 3px;
}
.field span {
    font-size: 16x;
}
.email-input {
     border: 1px solid #ffffff;
    height: 40px;
    border-radius: 10px;
    width: 45%;
    padding-left: 12px;
    }
    .buttons-wrapper {
        display: flex;
        justify-content: center;
        align-items: center;
        flex-direction: column;
        width: 100%;
        margin-left: 12px;
        gap: 12px;
        margin-top: 40px;
    }
    .login-btn {
    background-color: #ffffff;
    border-radius: 12px;
    height: 45px;
    padding: 8px 12px;
    font-size: 15px;
    border: none;
    width: 35%;
       font-weight: 600;
     margin-right: 12px;
    }
    .login-btn:hover {
        background-color: #a9a9a9;
        cursor: pointer;
    }
    .create-account-btn {
        background-color: #90D5FF;
    border-radius: 12px;
    height: 45px;
    padding: 8px 12px;
    font-size: 15px;
    border: none;
    width: 35%;
       font-weight: 600;
     margin-right: 12px;
    }
    .create-account-btn:hover {
        background-color: #4169E1;
        cursor: pointer;
    }
</style>