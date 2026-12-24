<template>

</template>
<script setup>
import { ref, reactive, computed } from 'vue';
import { useAuthStore  } from '@/stores/AuthStore';

const loading = ref(false);
const error = ref(null);

const authStore = useAuthStore();
</script>
<style scoped>
</style>