<template>
<div class="container">
    <div class="register-card">
        <h2 class="register-title">Register Account</h2>
        <div class="user-details">
            <div class="field">
                <span class="register-field">Full name</span>
                <input type="text" class="email-input"/>
            </div>
            <div class="field">
                <span class="register-field">Email</span>
                <input type="email" class="email-input"/>
            </div>
            
        </div>

    </div>

</div>
</template>
<script setup>
import { ref, reactive, computed } from 'vue';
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
    width: 45%;
    background-color: #8F7258;
    border-radius: 10px;
}
.register-title {
    margin-left: auto;
    margin-right: auto;
    color: #ffffff;
}
.user-details {
    display: flex;
    width: 45%;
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
    gap: 2px;
}
.email-input {
    border: 1px solid #ffffff;
    height: 40px;
    border-radius: 10px;
    padding-left: 12px;
    }
</style>