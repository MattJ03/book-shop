<template>
<div class="container">
    <form class="register-card" @submit.prevent="registerUser">
        <h2 class="register-title">Register Account</h2>
        <div class="user-details">
            <div class="field">
                <span class="register-field">Full name</span>
                <input type="text" class="email-input" v-model="formDetails.name"/>
                <span class="error-text" v-if="errors.name"> {{ errors.name }}</span>
            </div>
            <div class="field">
                <span class="register-field">Email</span>
                <input type="email" class="email-input" v-model="formDetails.email"/>
                <span class="error-text" v-if="errors.email"> {{  errors.email }}</span>
            </div>
            <div class="field">
                <span class="register-field">Age</span>
                <select class="age-dropdown" v-model="formDetails.age">
                    <option v-for="age in allAges"> {{ age }}</option>
                    <span class="error-text" v-if="errors.age"> {{ errors.age }}</span>
                </select>
            </div>
            <div class="passwords-row">
                <div class="field">
                    <span class="register-field">Password</span>
                    <input class="password-value" type="password" v-model="formDetails.password"/>
                    <span class="error-text" v-if="errors.password"> {{ errors.password }}</span>
                </div>
                <div class="hidden-password-field" v-if="formDetails.password">
                    <span class="register-field">Confirm password</span>
                    <input type="password" class="password-value" v-model="passwordConfirmation"/>
                    <span class="error-text" v-if="error-text"> {{ errors.passwordConfirmation }}</span>
                </div>
            </div>
        </div>
        <div class="buttons-wrapper">
            <button class="move-to-login" @click="moveToLogin">Move to login</button>
            <button class="register-btn">Register</button>
        </div>

    </form>

</div>
</template>
<script setup>
import { ref, reactive, computed } from 'vue';
import { useAuthStore } from '../stores/AuthStore';
import router from '../router/index';


const loading = ref(false);
const error = ref(null);
const authStore = useAuthStore();
const allAges = ref(Array.from({ length: 121 }, (_, i) => i));

const formDetails = reactive({
    name: '',
    email: '',
    age: null,
    password: null,
});
const passwordConfirmation = ref(null);
const errors = reactive({
    name: '',
    email: '',
    age: '',
    password: '',
    passwordConfirmation: ''
});


function validation() {
    let valid = true;
    errors.name = formDetails.name ? '' : 'please enter a name';
    errors.email = formDetails.email ? '' : 'please enter an email';
    errors.age = formDetails.age ? '' : 'please enter a age';
    errors.password = formDetails.password ? '' : 'please enter a password';
    errors.passwordConfirmation = formDetails.passwordConfirmation ? '' : 'please enter a password confirmation';

    if(!formDetails.name || !formDetails.age || !formDetails.email || !formDetails.password || !passwordConfirmation.value) {
        valid = false;
    }

    return valid;
}

const registerUser = async () => {
    if(!validation()) {
        console.log('invalid registration');
        return;
    }
    loading.value = true;
    try {
        await authStore.registerUser(formDetails);
        await router.push({
            name: 'login',
        });
    } catch(err) {
        error.value = err.response?.data?.message || 'failed to register user';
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
        error.value = err.response?.data?.message || 'failed to move to login';
    } finally {
        loading.value = false;
    }
}
</script>
<style scoped>
.container {
    display: flex;
    width: 100%;
    flex-direction: column;
}
.register-card {
    display: flex;
    flex-direction: column;
    margin: auto;
    margin-top: 80px;
    width: 40%;
    background-color: #8F7258;
    border-radius: 10px;
    padding-bottom: 20px;
}
.register-title {
    margin-left: auto;
    margin-right: auto;
    color: #ffffff;
}
.user-details {
    display: flex;
    gap: 35px;
    flex-direction: column;
    margin-left: 18px;
    margin-top: 60px;
    color: #ffffff;
    font-size: 20px;
}
.field {
    display: flex;
    flex-direction: column;
    gap: 3px;
}
.email-input {
    border: 1px solid #ffffff;
    height: 40px;
    border-radius: 10px;
    width: 45%;
    padding-left: 12px;
    }
.age-dropdown {
        width: fit-content;
        padding: 6px 8px;
        font-size: 15px;
        font-weight: 400;
        border: 1px solid #ffffff;
        border-radius: 10px;
    }
   .passwords-row {
  display: flex;
  flex-direction: row;
  gap: 20px;
  align-items: stretch;
 width: fit-content;
}

.passwords-row .field,
.passwords-row .hidden-password-field {
  flex: 1 1 0;
  min-width: 0;
}

.password-value {
  border: 1px solid #ffffff;
  height: 40px;
  border-radius: 10px;
  width: 100%;
  padding-left: 12px;
  box-sizing: border-box;
}
.buttons-wrapper {
    display: flex;
    justify-content: right;
    width: 100%;
    margin-top: 40px;
    padding-right: 18px;
    gap: 12px;
}
.register-btn {
    background-color: #ffffff;
    border-radius: 12px;
    height: 45px;
    padding: 8px 12px;
    font-size: 15px;
    border: none;
     margin-right: 12px;
}
.register-btn:hover {
    background-color: #a9a9a9;
    cursor: pointer;
}
.error.text {
    color: #ff0000;
}
.move-to-login {
    border-radius: 10px;
    background-color: #0000FF;
    color: #ffffff;
    font-size: 15px;
    padding: 8px 12px;
    border: 1px solid #0000FF;
}
.move-to-login:hover {
    background-color: #000080;
    cursor: pointer;
}
</style>