<template>
    <div class="container">
        <div class="login-card">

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
}
</style>