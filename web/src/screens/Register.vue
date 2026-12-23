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
            <div class="field">
                <span class="register-field">Age</span>
                <select class="age-dropdown">
                    <option v-for="age in allAges"> {{ age }}</option>
                </select>
            </div>
            <div class="passwords-row">
                <div class="field">
                    <span class="register-field">Password</span>
                    <input class="password-value" type="password"/>
                </div>
                <div class="hidden-password-field">
                    <span class="register-field">Confirm password</span>
                    <input type="password" class="password-value"/>
                </div>
            </div>
        </div>

    </div>

</div>
</template>
<script setup>
import { ref, reactive, computed } from 'vue';


const allAges = ref(Array.from({ length: 121 }, (_, i) => i));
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
  width: 80%;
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
</style>