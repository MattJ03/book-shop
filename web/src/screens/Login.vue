<template>
    <div class="container">
        <div class="login-card">
            <h2 class="login-header">Login</h2>
            <div class="user-details">
                <div class="field">
                    <span class="field-title">Email</span>
                    <input type="email" class="email-input"
                </div>
                <div class="field">
                    <span class="field-title">Password</span>
                    <input type="password" class="email-input"/>
                </div>
            </div>
        </div>
    </div>

</template>
<script setup>
import { ref, reactive, computed } from 'vue';
import { useAuthStore  } from '@/stores/AuthStore';

const loading = ref(false);
const error = ref(null);

const authStore = useAuthStore();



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
</style>